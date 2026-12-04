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

    Public Class TransformsGeneratorUtil
        Public f_logUtil As LogUtil
        Public Shared f_instance As TransformsGeneratorUtil

        Shared Sub New()
            TransformsGeneratorUtil.f_instance = New TransformsGeneratorUtil()
        End Sub

        Private Sub jfields_TransformsGeneratorUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As TransformsGeneratorUtil
        Return TransformsGeneratorUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_TransformsGeneratorUtil()
        End Sub
    

        Public Overridable Overloads Function generateComponentsFromObjectConfig(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface, ByVal group As String) As String
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Started Group: " & JR.str(group), Me, "generateComponentsFromObjectConfig(2)")
        End If
        Dim transformInfoObjectConfigInterface_ As TransformInfoObjectConfigInterface = transformInfoInterface_.getObjectConfigInterface()
        Dim result As String = Me.generateComponentsFromObjectConfig(abeClientInformation, transformInfoObjectConfigInterface_, transformInfoInterface_, group)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("End Group: " & JR.str(group), Me, "generateComponentsFromObjectConfig(2)")
        End If
        Return result
        End Function
    

        Public Overridable Overloads Function generateComponentsFromObjectConfig(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoObjectConfigInterface_ As TransformInfoObjectConfigInterface, ByVal transformInfoInterface_ As TransformInfoInterface, ByVal group As String) As String
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Started Group: " & JR.str(group), Me, "generateComponentsFromObjectConfig()")
        End If
        Dim transformInfoObjectConfigComponentVector As BasicArrayList = transformInfoObjectConfigInterface_.getTransformsGroup(group)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Processing ")
            stringBuffer.appendint(transformInfoObjectConfigComponentVector.size())
            stringBuffer.append(" Components Group: ")
            stringBuffer.append(group)
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "generateComponentsFromObjectConfig()")
        End If
        If transformInfoObjectConfigComponentVector.size() < 1 Then
            Throw JR.toThrow(New JException("No Pages Generated For Template."))
        End If
        Dim size As Integer = transformInfoObjectConfigComponentVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim transformInfoObjectConfigComponent As TransformInfoDomNode = CType(transformInfoObjectConfigComponentVector.[get](index), TransformInfoDomNode)
            TransformGeneratorUtil.getInstance().generate(abeClientInformation, transformInfoObjectConfigComponent, transformInfoInterface_)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Done Group: " & JR.str(group), Me, "generateComponentsFromObjectConfig()")
        End If
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("<!-- Generated all template views successfully for View: ")
        stringBuffer.append(transformInfoInterface_.getName())
        stringBuffer.append("-->")
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

