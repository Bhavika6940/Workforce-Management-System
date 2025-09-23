import { fetchDownloadResume, fetchUploadResume, fetchViewResume } from "../../application/features/resume/resumeThunk";
import { useAppSnackbar } from "../../application/hooks/useAppSnackbar";
import { useAppDispatch } from "../../application/store/hook";


export const useResume = () => {
    const dispatch = useAppDispatch();
    const {showMessage } = useAppSnackbar();

    const uploadResume = async(data: FormData, onSuccess?: () => void) => {
        const result =await dispatch(fetchUploadResume(data));

        if(fetchUploadResume.fulfilled.match(result)) {
            showMessage(result.payload.message, "success");
            onSuccess?.();
        }
        else {
            showMessage(result.payload as string, "error");
        }
    };

  const viewResume = async (id: number, onSuccess?: (url: string) => void) => {
    const result = await dispatch(fetchViewResume(String(id)));

    if (fetchViewResume.fulfilled.match(result)) {
      const resumeUrl = result.payload as string;
      showMessage("Resume fetched successfully", "success");
      onSuccess?.(resumeUrl);
    } 
    else {
      showMessage(result.payload as string, "error");
    }
  };

  const downloadResume = async (id: number) => {
      const result = await dispatch(fetchDownloadResume(String(id)));

      if (fetchDownloadResume.fulfilled.match(result)) {
        showMessage(result.payload as string, "success");
      } 
      else {
        showMessage(result.payload as string, "error");
      }
  };

  return { uploadResume, viewResume, downloadResume };
}


  