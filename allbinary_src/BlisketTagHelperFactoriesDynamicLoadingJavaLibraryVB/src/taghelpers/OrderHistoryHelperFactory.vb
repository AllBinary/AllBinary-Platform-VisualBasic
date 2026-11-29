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

    Public Class OrderHistoryHelperFactory
        Public Const f_CLASSNAME As String = "taghelpers.OrderHistoryHelper"
        Public Const f_FACTORYNAME As String = "taghelpers.OrderHistoryHelperFactory"
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal hashMap As HashMap, ByVal pageContext As PageContext) As Object
        Return HelperFactory.getInstance(OrderHistoryHelperFactory.f_FACTORYNAME, OrderHistoryHelperFactory.f_CLASSNAME, hashMap, pageContext)
        End Function
    End Class

End Namespace

