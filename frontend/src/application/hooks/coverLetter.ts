import { fetchDownloadCoverLetter, fetchUploadCoverLetter, fetchViewCoverLetter } from "../../application/features/coverLetter/coverLetterThunk";
import { useAppSnackbar } from "../../application/hooks/useAppSnackbar";
import { useAppDispatch } from "../../application/store/hook";

export const useCoverLetter = () => {
    const dispatch = useAppDispatch();
    const {showMessage } = useAppSnackbar();

    const uploadCoverLetter = async(data: FormData, onSuccess?: () => void) => {
        const result =await dispatch(fetchUploadCoverLetter(data));

        if(fetchUploadCoverLetter.fulfilled.match(result)) {
            showMessage(result.payload.message, "success");
            onSuccess?.();
        }
        else {
            showMessage(result.payload as string, "error");
        }
    };

    const viewCoverLetter = async (id: number, onSuccess?: (url: string) => void) => {
        const result = await dispatch(fetchViewCoverLetter(String(id)));
    
        if (fetchViewCoverLetter.fulfilled.match(result)) {
          const coverLetterUrl = result.payload as string;
          showMessage("CoverLetter fetched successfully", "success");
          onSuccess?.(coverLetterUrl);
        } else {
          showMessage(result.payload as string, "error");
        }
    };

    const downloadCoverLetter = async (id: number) => {
          const result = await dispatch(fetchDownloadCoverLetter(String(id)));
    
          if (fetchDownloadCoverLetter.fulfilled.match(result)) {
            showMessage(result.payload as string, "success");
          } 
          else {
            showMessage(result.payload as string, "error");
          }
    };
    
    return { uploadCoverLetter, viewCoverLetter, downloadCoverLetter };
}