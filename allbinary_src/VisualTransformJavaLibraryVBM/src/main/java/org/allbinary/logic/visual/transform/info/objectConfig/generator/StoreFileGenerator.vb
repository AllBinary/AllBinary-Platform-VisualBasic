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

    Public Class StoreFileGenerator
        Inherits TransformInfoObjectConfigGenerator
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_output As String
        Public f_fileAbPath As AbPath
        Public f_file As AbFile

        Private Sub jfields_StoreFileGenerator()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface As TransformInfoInterface)
            Me.jfields_StoreFileGenerator()
        Dim httpTransformInfoInterface As TransformInfoHttpInterface = CType(transformInfoInterface, TransformInfoHttpInterface)
        Dim weblisketSession As WeblisketSession = New WeblisketSession(httpTransformInfoInterface.getPropertiesHashMap(), httpTransformInfoInterface.getPageContext())
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(URLGLOBALS.getWebappPath())
        stringBuffer.append(weblisketSession.getStoreName())
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        Dim abPath As AbPath = New AbPath(JR.toString(stringBuffer), StringUtil.getInstance().f_EMPTY_STRING)
        Dim fileName As String = CType(httpTransformInfoInterface.getPropertiesHashMap().[get](InputOutputTypeData.getInstance().f_FILE), String)
        Dim stringValidationUtil As StringValidationUtil = StringValidationUtil.getInstance()
        If stringValidationUtil.isEmpty(fileName) Then
            Dim transformInfoHttpStoreInterface As TransformInfoHttpStoreInterface = CType(transformInfoInterface, TransformInfoHttpStoreInterface)
            fileName = JString.substring(transformInfoInterface.getName(), JString.length(transformInfoHttpStoreInterface.getStoreName()) + 1)
            Dim outputMappingHashMap As HashMap = StdUtil.getInstance().createHashMap()
            outputMappingHashMap.put(TransformInfosData.getInstance().f_PREVIEW, "Preview")
            outputMappingHashMap.put(TransformInfosData.getInstance().f_SMALL_PREVIEW, "SmallPreview")
            outputMappingHashMap.put(CommonSeps.getInstance().f_SPACE, StringUtil.getInstance().f_EMPTY_STRING)
            Dim replace As Replace = New Replace(outputMappingHashMap)
            fileName = replace.all(fileName)
        End If
        If stringValidationUtil.isEmpty(fileName) Then
            Throw JR.toThrow(New JException("TransformInfoObjectConfigGenerator FileName Not Specified"))
        End If
        Dim tempOutput As String = CType(httpTransformInfoInterface.getPropertiesHashMap().[get](InputOutputTypeData.getInstance().f_NAME), String)
        If stringValidationUtil.isEmpty(tempOutput) Then
            tempOutput = InputOutputTypeData.getInstance().f_DEFAULT
        End If
        Me.f_output = tempOutput
        If stringValidationUtil.isEmpty(Me.f_output) Then
            Throw JR.toThrow(New JException("TransformInfoObjectConfigGenerator Output=extension Not Specified"))
        End If
        stringBuffer = New StringMaker()
        stringBuffer.append(fileName)
        stringBuffer.append(AbPathData.getInstance().f_EXTENSION_SEP)
        stringBuffer.append(Me.f_output)
        abPath = New AbPath(JR.toString(abPath), JR.toString(stringBuffer))
        Me.f_fileAbPath = abPath
        Me.f_file = AbFile.createAbFileFromAbPath(Me.f_fileAbPath)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("File: " & JR.str(JR.toString(Me.f_fileAbPath)), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Overloads Overrides Function process(ByVal input As String) As String
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Processing", Me, Me.f_commonStrings.f_PROCESS)
        End If
        If Not (Me.f_file.exists()) Then
            Me.f_file.createNewFile()
        End If
        If Me.f_file.exists() Then
            Dim inputStream As InputStream = New ByteArrayInputStream(JString.getBytes(input))
            FileUtil.getInstance().write(inputStream, Me.f_file)
        Else
            Throw JR.toThrow(New JException("Could Not Create: " & JR.str(JR.toString(Me.f_fileAbPath))))
        End If
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Processed", Me, Me.f_commonStrings.f_PROCESS)
        End If
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    End Class

End Namespace

