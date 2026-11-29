' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class ImageTool
        Public f_logUtil As LogUtil

        Private Sub jfields_ImageTool()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_ImageTool()
        End Sub
    

        Public Shared Overloads Sub main(ByVal args As String())
        EventQueue.invokeLater(New ImageTool_jAnon1())
        End Sub
    End Class

    Public Class ImageTool_jAnon1
        Inherits ARunnable

        Public Sub New()
            MyBase.New()
        End Sub

        Public Overloads Overrides Sub run()
                Dim logUtil As LogUtil = LogUtil.getInstance()
                Dim commonStrings As CommonStrings = CommonStrings.getInstance()
                Try
                    logUtil.putF(commonStrings.f_START, Me, commonStrings.f_RUN)
                    Call New ImageToolJFrame().setVisible(True)
                Catch jex1 As System.Exception
                    Dim jt1 As Object = JR.throwable(jex1)
                    If TypeOf jt1 Is JException Then
                        Dim e As JException = jt1
                    logUtil.put(commonStrings.f_EXCEPTION, Me, commonStrings.f_RUN, e)
                    Else
                        Throw
                    End If
                End Try
        End Sub
    End Class

End Namespace

