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

    Public Class StoreFrontHelper
        Inherits TagHelper
        Public f_storeFrontInterface As StoreFrontInterface
        Public f_currentLocation As String
        Public f_currentHomeLocation As String
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
        Dim storeName As String = CType(hashMap.[get](StoreFrontData.getInstance().f_NAME), String)
        If storeName IsNot Nothing Then
            Me.f_storeFrontInterface = StoreFrontFactory.getInstance(storeName)
            Me.f_currentLocation = New Replace(CommonSeps.getInstance().f_SPACE, "%20").all(JR.str(Me.f_storeFrontInterface.getCurrentHostName()) & JR.str(Me.f_storeFrontInterface.getCurrentHostNamePath()))
            Me.f_currentHomeLocation = New Replace(CommonSeps.getInstance().f_SPACE, "%20").all(JR.str(Me.f_storeFrontInterface.getCurrentHomeHostName()) & JR.str(Me.f_storeFrontInterface.getCurrentHomeHostNamePath()))
        Else
            Dim stringUtil_ As StringUtil = StringUtil.getInstance()
            Me.f_storeFrontInterface = New StoreFront()
            Me.f_currentLocation = stringUtil_.f_EMPTY_STRING
            Me.f_currentHomeLocation = stringUtil_.f_EMPTY_STRING
        End If
        End Sub
    

        Public Overridable Overloads Function getCurrentLocation() As String
        Return Me.f_currentLocation
        End Function
    

        Public Overridable Overloads Function getCurrentHomeLocation() As String
        Return Me.f_currentHomeLocation
        End Function
    End Class

End Namespace

