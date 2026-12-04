' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class ImageIOUtil

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function read(ByVal file_ As AbFile) As BufferedImage
        Return ImageIO.read(AbFileNativeUtil.[get](file_))
        End Function
    

        Public Shared Overloads Function write(ByVal renderedImage As RenderedImage, ByVal name As String, ByVal file_ As AbFile) As Boolean
        Return ImageIO.write(renderedImage, name, AbFileNativeUtil.[get](file_))
        End Function
    End Class

End Namespace

