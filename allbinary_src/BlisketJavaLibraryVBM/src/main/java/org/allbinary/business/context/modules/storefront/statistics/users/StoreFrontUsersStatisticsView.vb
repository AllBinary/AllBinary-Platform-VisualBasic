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

    Public Class StoreFrontUsersStatisticsView
        Implements DomNodeInterface
        Public f_storeFrontUsersStatisticsInterface As StoreFrontUsersStatisticsInterface
    

        Public Sub New(ByVal storeFrontUsersStatisticsInterface_ As StoreFrontUsersStatisticsInterface)
        Me.f_storeFrontUsersStatisticsInterface = storeFrontUsersStatisticsInterface_
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim hashMap As HashMap = Me.f_storeFrontUsersStatisticsInterface.toHashMap()
        Dim node_ As Node = ModDomHelper.createNameValueNodes(document_, StoreFrontUsersStatisticsData.getInstance().f_NAME, hashMap)
        Return node_
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

