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

    Public Class BasicStoreFrontsEntity
        Inherits InitSql
        Public f_logUtil As LogUtil
        Public f_tableName As String

        Private Sub jfields_BasicStoreFrontsEntity()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_tableName = "storefronts"
        End Sub
    

        Public Sub New()
            MyBase.New(New UserDbInitInfo())
            Me.jfields_BasicStoreFrontsEntity()
        
        Me.setTable(Me.f_tableName)
        End Sub
    

        Public Overridable Overloads Function getStoreFrontInterface(ByVal name As String) As BasicStoreFrontInterface
        Dim keysAndValues As HashMap = StdUtil.getInstance().createHashMap()
        keysAndValues.put(StoreFrontData.getInstance().f_NAME, name)
        Dim storeHashMap As HashMap = MyBase.getRow(keysAndValues)
        If storeHashMap Is Nothing Then
        Throw JR.toThrow(New JException("No Such Store: " & JR.str(name)))
        End If
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_FACTORYERROR) Then
            Me.f_logUtil.putF("StoreFront: " & JR.str(JR.toString(storeHashMap)), Me, "getStore()")
        End If
        Return CType(New BasicStoreFront(storeHashMap), BasicStoreFrontInterface)
        End Function
    End Class

End Namespace

