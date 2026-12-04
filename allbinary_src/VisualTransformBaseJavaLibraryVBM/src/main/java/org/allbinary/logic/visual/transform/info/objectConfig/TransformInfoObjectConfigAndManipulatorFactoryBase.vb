' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class TransformInfoObjectConfigAndManipulatorFactoryBase
        Implements TransformInfoObjectConfigAndManipulatorFactoryInterface
        Public f_commonStrings As CommonStrings

        Public Sub New()
            Me.jfields_TransformInfoObjectConfigAndManipulatorFactoryBase()
        End Sub

        Private Sub jfields_TransformInfoObjectConfigAndManipulatorFactoryBase()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface, ByVal objectConfigFileAbPath As AbPath) As TransformInfoObjectConfigInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface) As TransformInfoObjectConfigInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface, ByVal document_ As Document) As TransformInfoObjectConfigInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function

        Private Function jimpl_TransformInfoObjectConfigAndManipulatorFactoryInterface_getInstance_1(ByVal jp0 As AbeClientInformationInterface, ByVal jp1 As TransformInfoInterface, ByVal jp2 As AbPath) As TransformInfoObjectConfigInterface Implements TransformInfoObjectConfigAndManipulatorFactoryInterface.getInstance
            Return Me.getInstance(jp0, jp1, jp2)
        End Function

        Private Function jimpl_TransformInfoObjectConfigAndManipulatorFactoryInterface_getInstance_2(ByVal jp0 As AbeClientInformationInterface, ByVal jp1 As TransformInfoInterface) As TransformInfoObjectConfigInterface Implements TransformInfoObjectConfigAndManipulatorFactoryInterface.getInstance
            Return Me.getInstance(jp0, jp1)
        End Function

        Private Function jimpl_TransformInfoObjectConfigAndManipulatorFactoryInterface_getInstance_3(ByVal jp0 As AbeClientInformationInterface, ByVal jp1 As TransformInfoInterface, ByVal jp2 As Document) As TransformInfoObjectConfigInterface Implements TransformInfoObjectConfigAndManipulatorFactoryInterface.getInstance
            Return Me.getInstance(jp0, jp1, jp2)
        End Function
    End Class

End Namespace

