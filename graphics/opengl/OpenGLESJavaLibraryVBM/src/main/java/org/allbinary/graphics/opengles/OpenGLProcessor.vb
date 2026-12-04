' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class OpenGLProcessor
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings

        Public Sub New()
            Me.jfields_OpenGLProcessor()
        End Sub

        Private Sub jfields_OpenGLProcessor()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Overridable Overloads Sub process(ByVal gl_ As GL10)
        End Sub
    End Class

End Namespace

