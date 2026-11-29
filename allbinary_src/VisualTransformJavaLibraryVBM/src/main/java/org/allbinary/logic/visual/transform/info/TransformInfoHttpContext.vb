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

    Public Class TransformInfoHttpContext
        Inherits TransformInfoHttp
        Public f_logUtil As LogUtil

        Private Sub jfields_TransformInfoHttpContext()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal databaseHashMap As HashMap, ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
            MyBase.New(databaseHashMap, propertiesHashMap, pageContext)
            Me.jfields_TransformInfoHttpContext()
        
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Database HashMap: ")
            stringBuffer.append(JR.toString(databaseHashMap))
            stringBuffer.append(("" & ChrW(10) & "Properties HashMap: "))
            stringBuffer.append(JR.toString(propertiesHashMap))
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        Me.setStoreName(StringUtil.getInstance().f_EMPTY_STRING)
        End Sub
    

        Public Sub New(ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
            MyBase.New(propertiesHashMap, pageContext)
            Me.jfields_TransformInfoHttpContext()
        
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Properties HashMap: " & JR.str(JR.toString(propertiesHashMap)), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        Me.setStoreName(StringUtil.getInstance().f_EMPTY_STRING)
        End Sub
    

        Public Overloads Function getPath() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(URLGLOBALS.getMainPath())
        stringBuffer.append(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH)
        stringBuffer.append(FREEBLISKET_PATH_GLOBALS.getInstance().f_INSTALLPATH)
        stringBuffer.append(Me.getStoreName())
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overloads Overrides Function getTemplateFilePath() As AbPath
        Return New AbPath(Me.getPath(), Me.getTemplateFile())
        End Function
    

        Public Overloads Overrides Function getObjectConfigFilePath() As AbPath
        Return New AbPath(Me.getPath(), Me.getObjectConfigFile())
        End Function
    

        Public Overloads Overrides Function getDataFilePath() As AbPath
        Return New AbPath(Me.getPath(), Me.getDataFile())
        End Function
    End Class

End Namespace

