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

    Public Class StoreFrontView
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_storeFrontInterface As StoreFrontInterface

        Private Sub jfields_StoreFrontView()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal storeFrontInterface_ As StoreFrontInterface)
            Me.jfields_StoreFrontView()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.putF("Constructing: StoreFrontView for: " & JR.str(storeFrontInterface_.getName()), Me, commonStrings_.f_GET_INSTANCE)
        End If
        Me.f_storeFrontInterface = storeFrontInterface_
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim hashMap As HashMap = Me.f_storeFrontInterface.toHashMap()
        Dim storeFrontData_ As StoreFrontData = StoreFrontData.getInstance()
        hashMap.put(storeFrontData_.f_CURRENTHOMEHOSTNAME, Me.f_storeFrontInterface.getCurrentHomeHostName())
        hashMap.put(storeFrontData_.f_CURRENTHOMEHOSTNAMEPATH, Me.f_storeFrontInterface.getCurrentHomeHostNamePath())
        hashMap.put(storeFrontData_.f_CURRENTHOSTNAME, Me.f_storeFrontInterface.getCurrentHostName())
        hashMap.put(storeFrontData_.f_CURRENTHOSTNAMEPATH, Me.f_storeFrontInterface.getCurrentHostNamePath())
        hashMap.put(BasketData.f_NAME, Me.f_storeFrontInterface.getBasketName())
        Dim node_ As Node = ModDomHelper.createNameValueNodes(document_, storeFrontData_.f_NAME, hashMap)
        Return node_
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

