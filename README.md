\# ChatbotDialogFlow - AI Knowledge-Based Chatbot



\## Project Overview



ChatbotDialogFlow is an ASP.NET Core MVC web application that integrates Google Dialogflow to provide AI-powered chatbot responses. The chatbot first searches answers from a local knowledge base file and, if no match is found, retrieves responses from Dialogflow.



\## Technologies Used



\* ASP.NET Core MVC

\* Google Dialogflow

\* Google Cloud Platform (GCP)

\* Bootstrap

\* REST API



\## How to Run the Project in Visual Studio



\### Step 1: Open the Project



1\. Open \*\*Microsoft Visual Studio\*\*.

2\. Click \*\*Open a project or solution\*\*.

3\. Select the project `.sln` file.



\### Step 2: Build the Project



1\. Click \*\*Build\*\* → \*\*Build Solution\*\*.

2\. Verify the build completes successfully.



\### Step 3: Run the Project



1\. Press \*\*F5\*\* or click \*\*Start Debugging\*\*.

2\. Open the chatbot page in your browser.



\### Step 4: Verify Chatbot



1\. Enter a message in the chat window.

2\. The chatbot will first search the local knowledge base.

3\. If no matching answer is found, Dialogflow will generate the response.



\## Notes



\* Chatbot logic is implemented using Controllers and Services.

\* Knowledge-based responses are stored in the `knowledge.txt` file.

\* AI responses are managed through Google Dialogflow and Google Cloud Platform.



\## ChatBot Images

<p align="center">
  <img src="ChatbotDialogFlow\wwwroot\Images\Chat.png" alt="Chatbot Chat" width="45%">
  <img src="ChatbotDialogFlow\wwwroot\Images\ChatConversation.png" alt="Chatbot Home" width="45%">
</p>