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

    Public Class StoreFrontUsersStatistics
        Implements StoreFrontUsersStatisticsInterface
        Public f_totalNumberOfUsers As Object
        Public f_totalUsersByRoleHashMap As HashMap
    

        Public Sub New(ByVal storeFrontInterface_ As StoreFrontInterface)
        Me.f_totalUsersByRoleHashMap = StdUtil.getInstance().createHashMap()
        Dim userEntityInterface_ As UserEntityInterface = UserEntityFactory.getInstance()
        Dim userVector As BasicArrayList = userEntityInterface_.getCustomers()
        Me.f_totalNumberOfUsers = JR.boxLong(userVector.size())
        Dim size As Integer = userVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim userInterface_ As UserInterface = CType(userVector.[get](index), UserInterface)
            Dim nextUserRole As UserRole = userInterface_.getRole()
            Dim currentNumberOfUsersForRole As Object = Me.getNewTotal(nextUserRole)
            Me.f_totalUsersByRoleHashMap.put(nextUserRole, currentNumberOfUsersForRole)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Function getNewTotal(ByVal userRole_ As UserRole) As Object
        Dim numberOfUsersForRoleLong As Object = CObj(Me.f_totalUsersByRoleHashMap.[get](userRole_))
        If numberOfUsersForRoleLong Is Nothing Then
            numberOfUsersForRoleLong = JR.boxLong(0)
        End If
        Return JR.boxLong(JR.longValue(numberOfUsersForRoleLong) + 1)
        End Function
    

        Public Overridable Overloads Function getNumberOfUsers() As Object
        Return Me.f_totalNumberOfUsers
        End Function
    

        Public Overridable Overloads Function getNumberOfUsersByRole(ByVal role As String) As Object
        Dim totalForRole As Object = CObj(Me.f_totalUsersByRoleHashMap.[get](role))
        Return totalForRole
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(StoreFrontUsersStatisticsData.getInstance().f_NUMBEROFUSERS, JR.toString(Me.getNumberOfUsers()))
        Dim setOfUserRoles As [Set] = Me.f_totalUsersByRoleHashMap.keySet()
        Dim nextUserRole As UserRole = Nothing
        Dim userRoleArray As Object() = setOfUserRoles.toArray()
        Dim size As Integer = userRoleArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            nextUserRole = CType(userRoleArray(index), UserRole)
            Dim totalForRole As Object = CObj(Me.f_totalUsersByRoleHashMap.[get](nextUserRole))
            hashMap.put(JR.toString(nextUserRole), JR.toString(totalForRole))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return hashMap
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getKey() As Object
        Return Nothing
        End Function

        Private Function jimpl_StoreFrontUsersStatisticsInterface_getNumberOfUsers_1() As Object Implements StoreFrontUsersStatisticsInterface.getNumberOfUsers
            Return Me.getNumberOfUsers()
        End Function

        Private Function jimpl_StoreFrontUsersStatisticsInterface_getNumberOfUsersByRole_2(ByVal jp0 As String) As Object Implements StoreFrontUsersStatisticsInterface.getNumberOfUsersByRole
            Return Me.getNumberOfUsersByRole(jp0)
        End Function

        Private Function jimpl_TableMappingInterface_getKey_1() As Object Implements TableMappingInterface.getKey
            Return Me.getKey()
        End Function

        Private Function jimpl_TableMappingInterface_toVector_2() As BasicArrayList Implements TableMappingInterface.toVector
            Return Me.toVector()
        End Function

        Private Function jimpl_TableMappingInterface_toHashMap_3() As HashMap Implements TableMappingInterface.toHashMap
            Return Me.toHashMap()
        End Function
    End Class

End Namespace

