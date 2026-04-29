import { Button, Container, Stack, Typography } from "@mui/material";
import { useState } from "react";
import { Table } from "src/components";
import InsertProductModal from "./modals/InsertProductModal";
import {
  useDeleteProductMutation,
  useGetProductsQuery,
} from "src/redux/rtkquery/product";
import TableActions from "src/components/tableActions";
import { useSetIdModalToggle } from "src/hooks/useSetIdModalToggle";
import { GridColDef } from "@mui/x-data-grid";
import { ProductListRequest } from "src/redux/types";
import ConfirmationModal from "src/components/confirmationModal";

export default function Product() {
  const { currentId, modals, toggleModalAndId } =
    useSetIdModalToggle(initialModalState);
  const [productReq, setProductReq] = useState<ProductListRequest>({
    page: 0,
    pageSize: 10,
  });

  const { data, currentData, isLoading } = useGetProductsQuery(productReq, {
    selectFromResult: (params) => ({
      ...params,
      currentData: params.data?.items.find((item) => item.id === currentId),
    }),
  });
  const [deleteProduct] = useDeleteProductMutation();

  const columns: GridColDef[] = [
    {
      headerName: "Ad",
      field: "name",
      valueGetter: (_value, row) => row.name,
      flex: 1,
    },
    {
      headerName: "Təsvir",
      field: "description",
      valueGetter: (_value, row) => row.description,
      minWidth: 200,
      flex: 1,
    },
    {
      headerName: "Qiymet",
      field: "price",
      valueGetter: (_value, row) => row.price,
      minWidth: 110,
      flex: 1,
    },
    {
      width: 80,
      headerName: "",
      field: "actions",
      renderCell: ({ row }) => (
        <TableActions
          isEdit
          isDelete
          onEdit={() => {
            toggleModalAndId({ id: row.id, modalType: "insertProduct" });
          }}
          onDelete={() =>
            toggleModalAndId({ id: row.id, modalType: "deleteProduct" })
          }
        />
      ),
    },
  ];

  const handleProductDelete = () => {
    deleteProduct({id: currentId});
  };

  return (
    <>
      <Container
        sx={{
          padding: "12px 16px",
          backgroundColor: "#FFF",
          borderRadius: "4px",
        }}
      >
        <Typography variant="h5" mb={1.5}>
          Məhsul siyahısı
        </Typography>
        <Stack
          direction="row"
          justifyContent="space-between"
          alignItems="center"
          mb={1.5}
        >
          <Button
            variant="contained"
            onClick={() => toggleModalAndId({ modalType: "insertProduct" })}
          >
            Yeni Məhsul
          </Button>
        </Stack>
        <Table
          rows={data?.items}
          disableVirtualization
          columns={columns}
          loading={isLoading}
          rowCount={data?.totalCount || 0}
          paginationModel={{
            page: productReq.page,
            pageSize: productReq.pageSize,
          }}
          onPaginationModelChange={(model) => {
            setProductReq((prev) => ({ ...prev, ...model, page: model.page }));
          }}
        />
      </Container>
      <InsertProductModal
        open={modals.insertProduct}
        onClose={() => toggleModalAndId({ modalType: "insertProduct" })}
        currentData={currentData}
      />
      <ConfirmationModal
        open={modals.deleteProduct}
        onClose={() => toggleModalAndId({ modalType: "deleteProduct" })}
        title="Məhsulu Sil"
        content="Məhsulu silmək istədiyinizə əminmisiniz mi?"
        onConfirm={handleProductDelete}
      />
    </>
  );
}

const initialModalState = {
  insertProduct: false,
  deleteProduct: false,
};
