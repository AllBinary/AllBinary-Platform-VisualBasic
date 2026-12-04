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

    Public Class GroupLayerManagerListener
        Inherits LayerManagerEventListener
        Public f_logUtil As LogUtil
        Public f_list As BasicArrayList
        Public Shared f_SINGLETON As GroupLayerManagerListener

        Shared Sub New()
            GroupLayerManagerListener.f_SINGLETON = New GroupLayerManagerListener()
        End Sub

        Private Sub jfields_GroupLayerManagerListener()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As GroupLayerManagerListener
        Return GroupLayerManagerListener.f_SINGLETON
        End Function
    

        Public Sub New()
            Me.jfields_GroupLayerManagerListener()
        LayerManagerEventHandler.getInstance().addListener(Me)
        End Sub
    

        Public Overridable Overloads Sub clear()
        Dim groupList As BasicArrayList = Nothing
        Dim size As Integer = Me.f_list.size()
        If True Then
        Dim index As Integer = size - 1
        Do While index >= 0
            groupList = CType(Me.f_list.f_objectArray(index), BasicArrayList)
            groupList.clear()
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Function getGroupSizeFromInterface(ByVal groupInterfaceCompositeInterface_ As GroupInterfaceCompositeInterface) As Integer
        Dim groupInterfaceArray As Group() = groupInterfaceCompositeInterface_.getGroupInterface()
        Return Me.getGroupSize(groupInterfaceArray(0))
        End Function
    

        Public Overridable Overloads Function getGroupSize(ByVal groupInterface_ As Group) As Integer
        Dim id_ As Integer = CInt(groupInterface_.getGroupId())
        Return Me.getGroupSizeById(id_)
        End Function
    

        Public Overridable Overloads Function getList(ByVal groupInterface_ As Group) As BasicArrayList
        Dim id_ As Integer = CInt(groupInterface_.getGroupId())
        Return Me.getListById(id_)
        End Function
    

        Public Overloads Function getListById(ByVal groupId As Integer) As BasicArrayList
        Dim groupList As BasicArrayList = CType(Me.f_list.f_objectArray(groupId), BasicArrayList)
        Return groupList
        End Function
    

        Public Overloads Function getGroupSizeById(ByVal groupId As Integer) As Integer
        Dim groupList As BasicArrayList = CType(Me.f_list.f_objectArray(groupId), BasicArrayList)
        Dim size As Integer = groupList.size()
        Return size
        End Function
    

        Public Overridable Overloads Function areAllOtherGroupsEmpty(ByVal groupInterface_ As Group) As Boolean
        Dim id_ As Integer = CInt(groupInterface_.getGroupId())
        Dim size As Integer = Me.f_list.size()
        If True Then
        Dim index As Integer = size - 1
        Do While index >= 0
            If id_ <> index Then
                Dim groupSize As Integer = Me.getGroupSizeById(index)
                If groupSize <> 0 Then
                    Me.f_logUtil.putF(JR.toString(New StringMaker().append("Group Size: ").appendint(groupSize)), Me, "areAllOtherGroupsEmpty")
                    Return False
                End If
            End If
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        Return True
        End Function
    

        Public Overloads Function isIdInList(ByVal id_ As Integer, ByVal excludeGroupList As BasicArrayList) As Boolean
        Dim size As Integer = excludeGroupList.size()
        Dim groupInterfaceArray As Group() = Nothing
        Dim groupInterface_ As Group = Nothing
        Dim groupId As Integer = 0
        If True Then
        Dim index As Integer = size - 1
        Do While index >= 0
            groupInterfaceArray = CType(excludeGroupList.f_objectArray(index), Group())
            Dim size2 As Integer = groupInterfaceArray.Length
            If True Then
            Dim index2 As Integer = 0
            Do While index2 < size2
                groupInterface_ = groupInterfaceArray(index2)
                groupId = CInt(groupInterface_.getGroupId())
                If groupId = id_ Then
                    Return True
                End If
            jcontinue4:
                index2 += 1
            Loop
            End If
            jbreak4:
        jcontinue3:
            index -= 1
        Loop
        End If
        jbreak3:
        Return False
        End Function
    

        Public Overridable Overloads Function areAllOtherGroupsLessThan(ByVal excludeGroupList As BasicArrayList, ByVal maxSize As Integer) As Boolean
        Dim size As Integer = Me.f_list.size()
        If True Then
        Dim index As Integer = size - 1
        Do While index >= 0
            If Not (Me.isIdInList(index, excludeGroupList)) Then
                Dim groupSize As Integer = Me.getGroupSizeById(index)
                If groupSize >= maxSize Then
                    Return False
                End If
            End If
        jcontinue5:
            index -= 1
        Loop
        End If
        jbreak5:
        Return True
        End Function
    

        Public Overridable Overloads Sub init(ByVal total As Integer)
        Do While Me.f_list.size() <= (total + 1)
            Me.f_list.add(New BasicArrayListD())
        jcontinue6:
        Loop
        jbreak6:
        End Sub
    

        Public Overloads Overrides Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overloads Overrides Sub onCreateLayerManagerEvent(ByVal layerManagerEvent_ As LayerManagerEvent)
        Dim layerInterface_ As AllBinaryLayer = layerManagerEvent_.getLayerInterface()
        Dim groupInterfaceArray As Group() = layerInterface_.getGroupInterface()
        Dim size As Integer = groupInterfaceArray.Length
        Dim id_ As Integer = 0
        Dim groupList As BasicArrayList = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            id_ = CInt(groupInterfaceArray(index).getGroupId())
            groupList = CType(Me.f_list.f_objectArray(id_), BasicArrayList)
            If groupList Is Nothing Then
                Me.f_logUtil.putF(JR.toString(New StringMaker().append("id: ").appendint(id_)), Me, "onCreateLayerManagerEvent")
            End If
            If Not (groupList.contains(layerInterface_)) Then
                groupList.add(layerInterface_)
            Else
            End If
        jcontinue7:
            index += 1
        Loop
        End If
        jbreak7:
        End Sub
    

        Public Overloads Overrides Sub onDeleteLayerManagerEvent(ByVal layerManagerEvent_ As LayerManagerEvent)
        Dim layerInterface_ As AllBinaryLayer = layerManagerEvent_.getLayerInterface()
        Dim groupInterfaceArray As Group() = layerInterface_.getGroupInterface()
        Dim size As Integer = groupInterfaceArray.Length
        Dim id_ As Integer = 0
        Dim groupList As BasicArrayList = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            id_ = CInt(groupInterfaceArray(index).getGroupId())
            groupList = CType(Me.f_list.f_objectArray(id_), BasicArrayList)
            groupList.remove(layerInterface_)
        jcontinue8:
            index += 1
        Loop
        End If
        jbreak8:
        End Sub
    

        Public Overridable Overloads Sub log()
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim GROUP_ As String = "Group: "
        Dim SPACE As String = CommonSeps.getInstance().f_SPACE
        Dim TOTAL_LABEL As String = CommonLabels.getInstance().f_TOTAL_LABEL
        Dim size As Integer = Me.f_list.size()
        If True Then
        Dim index As Integer = size - 1
        Do While index >= 0
            Dim groupList As BasicArrayList = CType(Me.f_list.f_objectArray(index), BasicArrayList)
            stringBuffer.append(GROUP_)
            stringBuffer.appendint(index)
            stringBuffer.append(SPACE)
            stringBuffer.append(TOTAL_LABEL)
            stringBuffer.appendint(groupList.size())
            stringBuffer.append(SPACE)
        jcontinue9:
            index -= 1
        Loop
        End If
        jbreak9:
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "log")
        End Sub
    End Class

End Namespace

