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

    Public Class ResourceUtil
        Public f_logUtil As LogUtil
        Public f_context As Object
        Public f_resources As Object
        Public f_hashMap As ABHashtable
        Public Shared f_instance As ResourceUtil

        Shared Sub New()
            ResourceUtil.f_instance = New ResourceUtil()
        End Sub

        Private Sub jfields_ResourceUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_context = NullUtil.getInstance().f_NULL_OBJECT
            Me.f_resources = NullUtil.getInstance().f_NULL_OBJECT
            Me.f_hashMap = StdUtil.getInstance().createHashtable()
        End Sub
    

        Public Shared Overloads Function getInstance() As ResourceUtil
        Return ResourceUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ResourceUtil()
        End Sub
    

        Public Overridable Overloads Sub setLoadingPaths(ByVal path As String, ByVal ext As String)
        Me.f_logUtil.putF(CommonStrings.getInstance().f_NOT_IMPLEMENTED, Me, "setLoadingPaths")
        End Sub
    

        Public Overridable Overloads Function getContext() As Context
        Return CType(Me.f_context, Context)
        End Function
    

        Public Overridable Overloads Sub setContextFromActivity(ByVal activity As Activity)
        Me.f_context = activity
        End Sub
    

        Public Overridable Overloads Sub setContext(ByVal aContext As Context)
        Me.f_context = aContext
        End Sub
    

        Public Overridable Overloads Function getResourceId(ByVal resource As String) As Object
        Dim value As Object = CObj(Me.f_hashMap.[get](resource))
        If Not JR.same(DebugFactory.getInstance(), NoDebug.getInstance()) Then
            PreLogUtil.put(JR.toString(New StringMaker().append(resource).append(CommonSeps.getInstance().f_COLON).append(JR.toString(value))), Me, "getResourceId")
        End If
        Return value
        End Function
    

        Public Overridable Overloads Sub addResource(ByVal resource As String, ByVal value As Object)
        If Not JR.same(DebugFactory.getInstance(), NoDebug.getInstance()) Then
            PreLogUtil.put(JR.toString(New StringMaker().append(resource).append(CommonSeps.getInstance().f_COLON).append(JR.toString(value))), Me, "addResource")
            If Me.containsDuplicate(resource, value) Then
                ForcedLogUtil.log(JR.toString(New StringMaker().append("Found Duplicate Resource: ").append(resource)), Me)
            End If
        End If
        Me.f_hashMap.put(resource, value)
        End Sub
    

        Public Overloads Function containsDuplicate(ByVal resource As String, ByVal value As Object) As Boolean
        Dim objectArray As Object() = HashtableUtil.getInstance().getKeysAsArray(Me.f_hashMap)
        If True Then
        Dim index As Integer = objectArray.Length
        Do While (JR.preDec(index)) >= 0
            Dim integer_ As Object = CObj(Me.f_hashMap.[get](CObj(objectArray(index))))
            If Not JR.same(resource, objectArray(index)) Then
                If Not JR.same(value, integer_) Then
                    If JR.intValue(value) = JR.intValue(integer_) Then
                        Return True
                    End If
                End If
            End If
        jcontinue1:
        Loop
        End If
        jbreak1:
        Return False
        End Function
    

        Public Overridable Overloads Sub setResources(ByVal resources As Resources)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("Resource Loader: ").append(JR.getClass(resources))), Me, "setResources")
        Me.f_resources = resources
        End Sub
    

        Public Overridable Overloads Function getResourceAsStream(ByVal resource As String) As InputStream
        Dim integer_ As Object = CObj(Me.f_hashMap.[get](resource))
        Dim id_ As Integer = JR.intValue(integer_)
        Dim resources As Resources = (CType(Me.f_resources, Resources))
        Dim inputStream_ As InputStream = resources.openRawResource(id_)
        If inputStream_ IsNot Nothing Then
            Return inputStream_
        End If
        Return inputStream_
        End Function
    End Class

End Namespace

