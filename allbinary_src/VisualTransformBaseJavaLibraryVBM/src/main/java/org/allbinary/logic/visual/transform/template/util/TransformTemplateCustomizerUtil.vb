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

    Public Class TransformTemplateCustomizerUtil
        Public f_logUtil As LogUtil
        Public f_CUSTOMIZER_NAME As String
        Public f_BODY_VIEWNAMEKEY As String
        Public f_TITLE_VIEWNAMEKEY As String
        Public f_GLOBALS_NEW As String
        Public f_GLOBALS_INSERT As String
        Public f_GLOBALS_DELETE As String
        Public f_GLOBALS_EDIT As String
        Public f_GLOBALS_UPDATE As String
        Public Shared f_instance As TransformTemplateCustomizerUtil

        Shared Sub New()
            TransformTemplateCustomizerUtil.f_instance = New TransformTemplateCustomizerUtil()
        End Sub

        Private Sub jfields_TransformTemplateCustomizerUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As TransformTemplateCustomizerUtil
        Return TransformTemplateCustomizerUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_TransformTemplateCustomizerUtil()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim SPACE As String = CommonSeps.getInstance().f_SPACE
        Me.f_CUSTOMIZER_NAME = JR.str(SPACE) & JR.str(CustomizerTransformInfoData.f_NAME)
        Me.f_BODY_VIEWNAMEKEY = JR.str(SPACE) & JR.str(BodyData.getInstance().f_VIEWNAMEKEY)
        Me.f_TITLE_VIEWNAMEKEY = JR.str(SPACE) & JR.str(TitleData.getInstance().f_VIEWNAMEKEY)
        Me.f_GLOBALS_NEW = JR.str(GLOBALS2.f_NEW) & JR.str(SPACE)
        Me.f_GLOBALS_INSERT = JR.str(commonStrings_.f_INSERT) & JR.str(SPACE)
        Me.f_GLOBALS_DELETE = JR.str(commonStrings_.f_DELETE_u6) & JR.str(SPACE)
        Me.f_GLOBALS_EDIT = JR.str(GLOBALS2.f_EDIT) & JR.str(SPACE)
        Me.f_GLOBALS_UPDATE = JR.str(commonStrings_.f_UPDATE) & JR.str(SPACE)
        End Sub
    

        Public Overridable Overloads Function getPageNameHack(ByVal viewName As String, ByVal storeName As String) As String
        Dim SPACE As String = CommonSeps.getInstance().f_SPACE
        Dim ONE_EMPTY_STRING_ARRAY As String() = StringUtil.getInstance().f_ONE_EMPTY_STRING_ARRAY
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(New String() {JR.str(viewName) & JR.str(SPACE)}, ONE_EMPTY_STRING_ARRAY)
        hashMap.put(New String() {JR.str(storeName) & JR.str(SPACE)}, ONE_EMPTY_STRING_ARRAY)
        hashMap.put(New String() {Me.f_CUSTOMIZER_NAME}, ONE_EMPTY_STRING_ARRAY)
        hashMap.put(New String() {Me.f_BODY_VIEWNAMEKEY}, ONE_EMPTY_STRING_ARRAY)
        hashMap.put(New String() {Me.f_TITLE_VIEWNAMEKEY}, ONE_EMPTY_STRING_ARRAY)
        hashMap.put(New String() {Me.f_GLOBALS_NEW}, ONE_EMPTY_STRING_ARRAY)
        hashMap.put(New String() {Me.f_GLOBALS_INSERT}, ONE_EMPTY_STRING_ARRAY)
        hashMap.put(New String() {Me.f_GLOBALS_DELETE}, ONE_EMPTY_STRING_ARRAY)
        hashMap.put(New String() {Me.f_GLOBALS_EDIT}, ONE_EMPTY_STRING_ARRAY)
        hashMap.put(New String() {Me.f_GLOBALS_UPDATE}, ONE_EMPTY_STRING_ARRAY)
        Dim replace_ As Replace = Nothing
        Dim rootViewName As String = replace_.all(viewName)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("RootViewName for ObjectConfig: " & JR.str(rootViewName), Me, "getPageNameHack")
        End If
        Return rootViewName
        End Function
    End Class

End Namespace

