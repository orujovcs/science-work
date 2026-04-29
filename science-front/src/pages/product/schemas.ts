import { InferType, string, object, number } from "yup";

export const productFormSchema = object({
  name: string().required(`Ad məlumatı məcburidir`),
  description: string().required(`Təsvir məcburidir`),
  price: number().required(`Qiymət məcburidir`),
});

export type ProductFormType = InferType<typeof productFormSchema>;
