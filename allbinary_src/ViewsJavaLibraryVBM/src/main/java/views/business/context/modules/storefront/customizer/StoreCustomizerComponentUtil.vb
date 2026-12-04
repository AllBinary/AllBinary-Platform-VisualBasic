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

    Public Class StoreCustomizerComponentUtil
        Public f_logUtil As LogUtil
        Public Shared f_instance As StoreCustomizerComponentUtil

        Shared Sub New()
            StoreCustomizerComponentUtil.f_instance = New StoreCustomizerComponentUtil()
        End Sub

        Private Sub jfields_StoreCustomizerComponentUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As StoreCustomizerComponentUtil
        Return StoreCustomizerComponentUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_StoreCustomizerComponentUtil()
        End Sub
    

        Public Overridable Overloads Function generate(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface) As String
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Generating Modified Views For: " & JR.str(transformInfoInterface_.getName()), Me, "generateModifiedViews()")
        End If
        Dim customizerUtil_ As CustomizerUtil = CustomizerUtil.getInstance()
        Dim allCustomizedViews As BasicArrayList = customizerUtil_.getTransformInfoObjectConfigGroupComponentNodes(transformInfoInterface_)
        Dim size As Integer = allCustomizedViews.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim nextTransformInfoInterface As TransformInfo = CType(allCustomizedViews.[get](index), TransformInfo)
            Dim allViewsToBeModified As BasicArrayList = customizerUtil_.getTransformInfoObjectConfigComponentNodesToCustomize(transformInfoInterface_, nextTransformInfoInterface)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("View or component that was modified by a Customizer: " & JR.str(nextTransformInfoInterface.getName()), Me, "generateModifiedViews()")
            End If
            Me.generate(abeClientInformation, transformInfoInterface_, allViewsToBeModified)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    

        Public Overloads Sub generate(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface, ByVal allViewsToBeModifiedVector As BasicArrayList)
        Dim customizerUtil_ As CustomizerUtil = CustomizerUtil.getInstance()
        Dim size As Integer = allViewsToBeModifiedVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim nextTransformInfoInterface As TransformInfo = CType(allViewsToBeModifiedVector.[get](index), TransformInfo)
            Dim specifiedTransformInfoInterface As TransformInfoInterface = customizerUtil_.getTransformInfoInterfaceToCustomize(transformInfoInterface_, nextTransformInfoInterface)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Retrieved: " & JR.str(specifiedTransformInfoInterface.getName()), Me, "generateModifiedViews()")
            End If
            TransformGeneratorUtil.getInstance().generate(abeClientInformation, nextTransformInfoInterface, specifiedTransformInfoInterface)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    End Class

End Namespace

