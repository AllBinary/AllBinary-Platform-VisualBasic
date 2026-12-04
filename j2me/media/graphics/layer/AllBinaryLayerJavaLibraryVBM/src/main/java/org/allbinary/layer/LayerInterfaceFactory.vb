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

    Public Class LayerInterfaceFactory
        Public f_logUtil As LogUtil
        Public f_list As BasicArrayList
        Public f_HASHTABLE_LABEL As String
        Public Shared f_SINGLETON As LayerInterfaceFactory

        Shared Sub New()
            LayerInterfaceFactory.f_SINGLETON = New LayerInterfaceFactory()
        End Sub

        Public Sub New()
            Me.jfields_LayerInterfaceFactory()
        End Sub

        Private Sub jfields_LayerInterfaceFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_list = BasicArrayListUtil.getInstance().getImmutableInstance()
            Me.f_HASHTABLE_LABEL = "Hashtable: "
        End Sub
    

        Public Shared Overloads Function getInstance() As LayerInterfaceFactory
        Return LayerInterfaceFactory.f_SINGLETON
        End Function
    

        Public Overridable Overloads Sub init()
        Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Function getNexInstance(ByVal hashtable_ As ABHashtable, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer) As AllBinaryLayer
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_HASHTABLE_LABEL).append(StringUtil.getInstance().toString(hashtable_))), Me, commonStrings_.f_GET_INSTANCE)
        Dim typeInteger As Object = CObj(hashtable_.[get](CObj(Layer.f_ID)))
        Dim layerInterfaceFactoryInterface_ As LayerInterfaceFactoryInterface = CType(Me.f_list.f_objectArray(JR.intValue(typeInteger) - 1), LayerInterfaceFactoryInterface)
        Return layerInterfaceFactoryInterface_.getNextInstance(hashtable_, x, y, z)
        End Function
    

        Public Overridable Overloads Sub add(ByVal layerInterfaceFactoryInterface_ As LayerInterfaceFactoryInterface)
        Me.f_list.add(layerInterfaceFactoryInterface_)
        End Sub
    End Class

End Namespace

