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

    Public Class CommandUriAction
        Public f_logUtil As LogUtil
        Public Shared f_instance As CommandUriAction

        Shared Sub New()
            CommandUriAction.f_instance = New CommandUriAction()
        End Sub

        Public Sub New()
            Me.jfields_CommandUriAction()
        End Sub

        Private Sub jfields_CommandUriAction()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As CommandUriAction
        Return CommandUriAction.f_instance
        End Function
    

        Public Overridable Overloads Sub add(ByVal command_ As Command, ByVal url As String)
        End Sub
    

        Public Overridable Overloads Sub process(ByVal command_ As Command)
        End Sub
    End Class

End Namespace

