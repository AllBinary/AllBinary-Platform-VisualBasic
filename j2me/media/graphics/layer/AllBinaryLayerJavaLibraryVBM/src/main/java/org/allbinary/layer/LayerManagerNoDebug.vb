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

    Public Class LayerManagerNoDebug
        Inherits LayerManagerLoggingBase
        Public Shared f_instance As LayerManagerNoDebug

        Shared Sub New()
            LayerManagerNoDebug.f_instance = New LayerManagerNoDebug()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As LayerManagerNoDebug
        Return LayerManagerNoDebug.f_instance
        End Function
    End Class

End Namespace

