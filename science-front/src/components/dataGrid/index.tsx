import { TablePaginationProps } from "@mui/material";
import {
  DataGrid,
  DataGridProps,
  gridPageCountSelector,
  GridPagination,
  useGridApiContext,
  useGridSelector,
} from "@mui/x-data-grid";
import MuiPagination from "@mui/material/Pagination";
import "./style.scss";

export default function Table(props: DataGridProps) {
  return (
    <DataGrid
      // autoPageSize
      columnHeaderHeight={36}
      rowHeight={36}
      disableRowSelectionOnClick
      localeText={{
        noRowsLabel: "Məlumat yoxdur",
      }}
      slots={{
        pagination: CustomPagination,
      }}
      slotProps={{
        loadingOverlay: {
          variant: 'skeleton',
          noRowsVariant: 'skeleton',
        },
      }}
      paginationMode="server"
      filterMode="server"
      filterModel={{
        items: [],
        quickFilterValues: [""],
      }}
      {...props}
    />
  );
}

function Pagination({
  page,
  onPageChange,
  className,
}: Pick<TablePaginationProps, "page" | "onPageChange" | "className">) {
  const apiRef = useGridApiContext();
  const pageCount = useGridSelector(apiRef, gridPageCountSelector);

  return (
    <MuiPagination
      color="primary"
      variant="outlined"
      shape="rounded"
      className={`${className} pagination`}
      count={pageCount}
      page={page + 1}
      onChange={(event, newPage) => {
        onPageChange(event as any, newPage  - 1);
      }}
    />
  );
}

function CustomPagination(props: any) {
  return <GridPagination ActionsComponent={Pagination} {...props} />;
}
